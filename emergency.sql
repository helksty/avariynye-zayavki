/* ============================================================
   БД «Учёт аварийных ремонтов в жилищном фонде»
   (ООО «Восточный», участок РЭУ №7)
   Имя базы данных: emergency
   СУБД: Microsoft SQL Server (подойдёт и Express).
   Таблицы соответствуют ER-диаграмме, 3НФ.
   Запускать целиком в SQL Server Management Studio.
   Скрипт не удаляет существующую базу. При необходимости
   используйте отдельную локальную копию базы данных.
   ============================================================ */
USE master;
GO
IF DB_ID(N'emergency') IS NOT NULL
BEGIN
    ALTER DATABASE emergency SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
END
GO
CREATE DATABASE emergency;
GO
USE emergency;
GO

/* ---------- 1. Справочники ---------- */
-- Должности сотрудников (диспетчер АДС, мастер, исполнители, руководитель)
CREATE TABLE Role (
    id_role INT IDENTITY(1,1) PRIMARY KEY,
    title NVARCHAR(60) NOT NULL UNIQUE
);
-- Статусы аварийной заявки (принята, назначена, в работе, устранена, закрыта)
CREATE TABLE Status (
    id_status INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(40) NOT NULL UNIQUE
);
-- Категории срочности и срок реагирования (выезд бригады) в минутах
CREATE TABLE Priority (
    id_priority INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(40) NOT NULL UNIQUE,
    response_minutes INT NOT NULL
        CONSTRAINT CK_Priority_minutes CHECK (response_minutes > 0)
);
-- Виды аварий: категория срочности и нормативный срок устранения в часах
CREATE TABLE EmergencyType (
    id_type INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(100) NOT NULL UNIQUE,
    id_priority INT NOT NULL
        CONSTRAINT FK_EmergencyType_Priority REFERENCES Priority(id_priority),
    normative_hours INT NOT NULL
        CONSTRAINT CK_EmergencyType_hours CHECK (normative_hours > 0)
);
-- Материалы, которые списываются при устранении аварий
CREATE TABLE Material (
    id_material INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(100) NOT NULL UNIQUE,
    unit NVARCHAR(10) NOT NULL
);

/* ---------- 2. Жилой фонд и жители ---------- */
CREATE TABLE House (
    id_house INT IDENTITY(1,1) PRIMARY KEY,
    street NVARCHAR(100) NOT NULL,
    house_number NVARCHAR(10) NOT NULL,
    CONSTRAINT UQ_House UNIQUE (street, house_number)
);
CREATE TABLE Apartment (
    id_apartment INT IDENTITY(1,1) PRIMARY KEY,
    id_house INT NOT NULL
        CONSTRAINT FK_Apartment_House REFERENCES House(id_house),
    number INT NOT NULL
        CONSTRAINT CK_Apartment_number CHECK (number > 0),
    CONSTRAINT UQ_Apartment UNIQUE (id_house, number)
);
CREATE TABLE Resident (
    id_resident INT IDENTITY(1,1) PRIMARY KEY,
    full_name NVARCHAR(150) NOT NULL,
    phone NVARCHAR(20) NULL,
    id_apartment INT NOT NULL
        CONSTRAINT FK_Resident_Apartment REFERENCES Apartment(id_apartment)
);

/* ---------- 3. Сотрудники (логин и пароль для входа в приложение) ---------- */
CREATE TABLE Employee (
    id_employee INT IDENTITY(1,1) PRIMARY KEY,
    full_name NVARCHAR(150) NOT NULL,
    login NVARCHAR(30) NOT NULL UNIQUE,
    password_hash CHAR(64) NOT NULL,   -- SHA-256 пароля в виде hex-строки
    id_role INT NOT NULL
        CONSTRAINT FK_Employee_Role REFERENCES Role(id_role)
);

/* ---------- 4. Аварийные заявки и акты ---------- */
-- Заявитель (id_resident) может быть неизвестен: аварию могли выявить
-- при обходе или сообщить ресурсоснабжающая организация
CREATE TABLE Emergency (
    id_emergency INT IDENTITY(1,1) PRIMARY KEY,
    created_at DATETIME NOT NULL
        CONSTRAINT DF_Emergency_created DEFAULT (GETDATE()),
    description NVARCHAR(500) NOT NULL,
    place NVARCHAR(100) NOT NULL,      -- место аварии: стояк, подвал, кровля и т.п.
    deadline DATETIME NOT NULL,        -- срок устранения по нормативу вида аварии
    id_house INT NOT NULL
        CONSTRAINT FK_Emergency_House REFERENCES House(id_house),
    id_resident INT NULL
        CONSTRAINT FK_Emergency_Resident REFERENCES Resident(id_resident),
    id_type INT NOT NULL
        CONSTRAINT FK_Emergency_Type REFERENCES EmergencyType(id_type),
    id_status INT NOT NULL
        CONSTRAINT FK_Emergency_Status REFERENCES Status(id_status),
    id_dispatcher INT NOT NULL
        CONSTRAINT FK_Emergency_Dispatcher REFERENCES Employee(id_employee),
    id_executor INT NULL
        CONSTRAINT FK_Emergency_Executor REFERENCES Employee(id_employee)
);
-- Один акт на одну аварию (связь 1:1 обеспечивает UNIQUE)
CREATE TABLE Act (
    id_act INT IDENTITY(1,1) PRIMARY KEY,
    id_emergency INT NOT NULL UNIQUE
        CONSTRAINT FK_Act_Emergency REFERENCES Emergency(id_emergency),
    completed_at DATETIME NOT NULL,
    cause NVARCHAR(200) NOT NULL,      -- причина аварии
    comment NVARCHAR(300) NULL         -- выполненные работы
);
-- Материалы в акте: связь «многие ко многим», составной ключ
CREATE TABLE ActMaterial (
    id_act INT NOT NULL
        CONSTRAINT FK_ActMaterial_Act REFERENCES Act(id_act),
    id_material INT NOT NULL
        CONSTRAINT FK_ActMaterial_Material REFERENCES Material(id_material),
    quantity DECIMAL(10,2) NOT NULL
        CONSTRAINT CK_ActMaterial_qty CHECK (quantity > 0),
    CONSTRAINT PK_ActMaterial PRIMARY KEY (id_act, id_material)
);
-- Индексы по внешним ключам, которые чаще всего используются в запросах
CREATE INDEX IX_Emergency_Status ON Emergency(id_status);
CREATE INDEX IX_Emergency_House ON Emergency(id_house);
CREATE INDEX IX_Emergency_Executor ON Emergency(id_executor);
GO

/* ---------- 5. Начальные данные ---------- */
INSERT INTO Role(title) VALUES (N'Диспетчер АДС'),(N'Мастер участка'),(N'Слесарь-сантехник'),(N'Электромонтёр'),(N'Кровельщик'),(N'Руководитель');
INSERT INTO Status(name) VALUES (N'Принята'),(N'Назначена'),(N'В работе'),(N'Устранена'),(N'Закрыта');
INSERT INTO Priority(name,response_minutes) VALUES (N'Критическая',30),(N'Высокая',60),(N'Средняя',120);
INSERT INTO EmergencyType(name,id_priority,normative_hours) VALUES
    (N'Течь или прорыв трубопровода, затопление',1,2),
    (N'Неисправность электропроводки в квартире',2,4),
    (N'Отсутствие электроснабжения в доме',1,3),
    (N'Отсутствие водоснабжения',2,24),
    (N'Засор канализации, подтопление подвала',2,8),
    (N'Отсутствие отопления, неисправность стояка',2,24),
    (N'Протечка кровли',3,24),
    (N'Повреждение остекления и дверей в подъезде',3,24);
INSERT INTO Material(name,unit) VALUES
    (N'Труба полипропиленовая',N'м'),
    (N'Фитинг полипропиленовый',N'шт'),
    (N'Кабель ВВГ 3x2,5',N'м'),
    (N'Автомат защиты',N'шт'),
    (N'Хомут ремонтный',N'шт'),
    (N'Мастика кровельная',N'кг'),
    (N'Ревизия канализационная',N'шт'),
    (N'Стекло оконное',N'м2');

-- Тестовые данные (вымышленные)
INSERT INTO House(street,house_number) VALUES
    (N'ул. Энергетиков',N'3'),(N'ул. Энергетиков',N'9'),(N'ул. Мира',N'14'),(N'ул. Гафури',N'6'),(N'ул. Школьная',N'21'),(N'ул. Парковая',N'4');
INSERT INTO Apartment(id_house,number) VALUES
    (1,12),(1,37),(1,64),(2,5),(2,18),(3,9),(3,33),(4,4),(4,27),(4,51),(5,8),(5,22),(6,15),(6,40);
INSERT INTO Resident(full_name,phone,id_apartment) VALUES
    (N'Иванова Марина Сергеевна',N'+7 900 000-10-01',1),
    (N'Петров Андрей Николаевич',N'+7 900 000-10-02',2),
    (N'Сидорова Елена Павловна',N'+7 900 000-10-03',3),
    (N'Кузьмин Олег Викторович',N'+7 900 000-10-04',4),
    (N'Белова Ирина Андреевна',N'+7 900 000-10-05',5),
    (N'Гаврилов Денис Ильич',N'+7 900 000-10-06',6),
    (N'Зайцева Ольга Юрьевна',N'+7 900 000-10-07',7),
    (N'Комаров Павел Сергеевич',N'+7 900 000-10-08',8),
    (N'Лебедева Нина Петровна',N'+7 900 000-10-09',9),
    (N'Новиков Артём Олегович',N'+7 900 000-10-10',10),
    (N'Орлова Татьяна Ивановна',N'+7 900 000-10-11',11),
    (N'Мартынов Игорь Андреевич',N'+7 900 000-10-12',12),
    (N'Назарова Алия Рифатовна',N'+7 900 000-10-13',13),
    (N'Фролова Светлана Викторовна',N'+7 900 000-10-14',14);
-- Сотрудники создаются локально администратором.
-- Пароли не включены в публичный скрипт.
-- Пример локального добавления:
-- INSERT INTO Employee(full_name,login,password_hash,id_role) VALUES
-- (N"ФИО", N"login", CONVERT(CHAR(64), HASHBYTES("SHA2_256", N"локальный_пароль"), 2), 1);
-- Аварийные заявки (время считается от текущего момента, поэтому часть заявок просрочена)
INSERT INTO Emergency(description,place,created_at,deadline,id_house,id_resident,id_type,id_status,id_dispatcher,id_executor) VALUES
    (N'Отключилось электричество в подъездах', N'вводно-распределительное устройство', DATEADD(HOUR,-4,GETDATE()), DATEADD(HOUR,-1,GETDATE()), 1, NULL, 3, 1, 1, NULL),
    (N'Выбивает автомат, нет света в квартире', N'кв., комната', DATEADD(HOUR,-60,GETDATE()), DATEADD(HOUR,-56,GETDATE()), 4, 10, 2, 5, 1, 5),
    (N'Сорвана входная дверь подъезда', N'3 подъезд, входная дверь', DATEADD(HOUR,-10,GETDATE()), DATEADD(HOUR,14,GETDATE()), 5, NULL, 8, 3, 1, 3),
    (N'Нет света во всём доме', N'вводно-распределительное устройство', DATEADD(HOUR,-44,GETDATE()), DATEADD(HOUR,-41,GETDATE()), 6, NULL, 3, 4, 1, 5),
    (N'Холодные батареи по стояку', N'кв., радиатор', DATEADD(HOUR,-4,GETDATE()), DATEADD(HOUR,20,GETDATE()), 2, 5, 6, 3, 1, 4),
    (N'Отключилось электричество в подъездах', N'вводно-распределительное устройство', DATEADD(HOUR,-14,GETDATE()), DATEADD(HOUR,-11,GETDATE()), 3, NULL, 3, 2, 1, 5),
    (N'Выбивает автомат, нет света в квартире', N'кв., кухня', DATEADD(HOUR,-50,GETDATE()), DATEADD(HOUR,-46,GETDATE()), 4, 10, 2, 5, 1, 5),
    (N'Сорвана входная дверь подъезда', N'1 подъезд, окно на лестнице', DATEADD(HOUR,-66,GETDATE()), DATEADD(HOUR,-42,GETDATE()), 1, NULL, 8, 4, 1, 3),
    (N'Прорыв трубы, затопление нижних этажей', N'2 этаж, стояк', DATEADD(HOUR,-23,GETDATE()), DATEADD(HOUR,-21,GETDATE()), 2, 5, 1, 2, 1, 4),
    (N'Холодные батареи по стояку', N'2 подъезд, стояк', DATEADD(HOUR,-20,GETDATE()), DATEADD(HOUR,4,GETDATE()), 4, 8, 6, 2, 1, 3),
    (N'Сорвана входная дверь подъезда', N'1 подъезд, окно на лестнице', DATEADD(HOUR,-22,GETDATE()), DATEADD(HOUR,2,GETDATE()), 1, NULL, 8, 5, 1, 3),
    (N'Течёт крыша, вода в квартире верхнего этажа', N'кровля над 1 подъездом', DATEADD(HOUR,-6,GETDATE()), DATEADD(HOUR,18,GETDATE()), 4, NULL, 7, 1, 1, NULL),
    (N'Сорвана входная дверь подъезда', N'2 подъезд, окно', DATEADD(HOUR,-23,GETDATE()), DATEADD(HOUR,1,GETDATE()), 4, NULL, 8, 5, 1, 3),
    (N'Подтопление подвала нечистотами', N'2 подъезд, стояк канализации', DATEADD(HOUR,-8,GETDATE()), DATEADD(HOUR,0,GETDATE()), 3, 6, 5, 3, 1, 3),
    (N'Искрит розетка, пахнет гарью', N'кв., коридор', DATEADD(HOUR,-7,GETDATE()), DATEADD(HOUR,-3,GETDATE()), 2, 4, 2, 5, 1, 5),
    (N'Нет света во всём доме', N'1 подъезд, щиток', DATEADD(HOUR,-24,GETDATE()), DATEADD(HOUR,-21,GETDATE()), 3, NULL, 3, 4, 1, 5),
    (N'Холодные батареи по стояку', N'подвал, стояк отопления', DATEADD(HOUR,-64,GETDATE()), DATEADD(HOUR,-40,GETDATE()), 3, 6, 6, 4, 1, 4),
    (N'Течёт крыша, вода в квартире верхнего этажа', N'кровля над 1 подъездом', DATEADD(HOUR,-67,GETDATE()), DATEADD(HOUR,-43,GETDATE()), 4, NULL, 7, 5, 1, 6),
    (N'Течёт труба, вода на полу', N'2 этаж, стояк', DATEADD(HOUR,-20,GETDATE()), DATEADD(HOUR,-18,GETDATE()), 2, 4, 1, 5, 1, 4),
    (N'Течь на стояке, сыреют стены', N'кв., кухня', DATEADD(HOUR,-18,GETDATE()), DATEADD(HOUR,-16,GETDATE()), 4, 10, 1, 5, 1, 4),
    (N'Течёт труба, вода на полу', N'2 этаж, стояк', DATEADD(HOUR,-21,GETDATE()), DATEADD(HOUR,-19,GETDATE()), 2, 4, 1, 3, 1, 4),
    (N'Холодные батареи по стояку', N'подвал, стояк отопления', DATEADD(HOUR,-68,GETDATE()), DATEADD(HOUR,-44,GETDATE()), 4, 8, 6, 5, 1, 4),
    (N'Разбито окно на лестничной клетке', N'3 подъезд, входная дверь', DATEADD(HOUR,-5,GETDATE()), DATEADD(HOUR,19,GETDATE()), 4, NULL, 8, 2, 1, 3),
    (N'Холодные батареи по стояку', N'кв., радиатор', DATEADD(HOUR,-8,GETDATE()), DATEADD(HOUR,16,GETDATE()), 4, 8, 6, 5, 1, 3),
    (N'Нет тепла в подъезде и квартирах', N'подвал, стояк отопления', DATEADD(HOUR,-17,GETDATE()), DATEADD(HOUR,7,GETDATE()), 4, 9, 6, 5, 1, 4),
    (N'Нет тепла в подъезде и квартирах', N'подвал, стояк отопления', DATEADD(HOUR,-21,GETDATE()), DATEADD(HOUR,3,GETDATE()), 3, NULL, 6, 3, 1, 3),
    (N'Нет холодной воды', N'3 подъезд, стояк', DATEADD(HOUR,-7,GETDATE()), DATEADD(HOUR,17,GETDATE()), 4, NULL, 4, 1, 1, NULL),
    (N'Разбито окно на лестничной клетке', N'2 подъезд, окно', DATEADD(HOUR,-1,GETDATE()), DATEADD(HOUR,23,GETDATE()), 3, NULL, 8, 1, 1, NULL),
    (N'Подтопление подвала нечистотами', N'2 подъезд, стояк канализации', DATEADD(HOUR,-63,GETDATE()), DATEADD(HOUR,-55,GETDATE()), 2, 4, 5, 5, 1, 4),
    (N'Нет тепла в подъезде и квартирах', N'подвал, стояк отопления', DATEADD(HOUR,-7,GETDATE()), DATEADD(HOUR,17,GETDATE()), 1, 2, 6, 3, 1, 4),
    (N'Нет горячей воды, давление отсутствует', N'1 подъезд, стояк ХВС', DATEADD(HOUR,-50,GETDATE()), DATEADD(HOUR,-26,GETDATE()), 4, 10, 4, 5, 1, 3),
    (N'Выбивает автомат, нет света в квартире', N'кв., комната', DATEADD(HOUR,-28,GETDATE()), DATEADD(HOUR,-24,GETDATE()), 6, NULL, 2, 5, 1, 5),
    (N'Нет тепла в подъезде и квартирах', N'2 подъезд, стояк', DATEADD(HOUR,-57,GETDATE()), DATEADD(HOUR,-33,GETDATE()), 5, 12, 6, 5, 1, 3),
    (N'Нет света во всём доме', N'вводно-распределительное устройство', DATEADD(HOUR,-5,GETDATE()), DATEADD(HOUR,-2,GETDATE()), 2, NULL, 3, 2, 1, 5),
    (N'Отключилось электричество в подъездах', N'1 подъезд, щиток', DATEADD(HOUR,-25,GETDATE()), DATEADD(HOUR,-22,GETDATE()), 5, NULL, 3, 5, 1, 5),
    (N'Течь на стояке, сыреют стены', N'подвал, стояк ХВС', DATEADD(HOUR,-24,GETDATE()), DATEADD(HOUR,-22,GETDATE()), 5, 12, 1, 1, 1, NULL),
    (N'Нет света во всём доме', N'вводно-распределительное устройство', DATEADD(HOUR,-1,GETDATE()), DATEADD(HOUR,2,GETDATE()), 4, NULL, 3, 1, 1, NULL),
    (N'Подтопление подвала нечистотами', N'подвал, выпуск', DATEADD(HOUR,-39,GETDATE()), DATEADD(HOUR,-31,GETDATE()), 4, 9, 5, 5, 1, 4),
    (N'Отключилось электричество в подъездах', N'1 подъезд, щиток', DATEADD(HOUR,-22,GETDATE()), DATEADD(HOUR,-19,GETDATE()), 1, NULL, 3, 2, 1, 5),
    (N'Нет света во всём доме', N'вводно-распределительное устройство', DATEADD(HOUR,-62,GETDATE()), DATEADD(HOUR,-59,GETDATE()), 5, NULL, 3, 4, 1, 5);
-- Акты для закрытых аварий и использованные материалы
INSERT INTO Act(id_emergency,completed_at,cause,comment) VALUES
    (2, DATEADD(HOUR,-39,GETDATE()), N'Перегрузка линии, повреждение изоляции', N'Авария устранена, подача ресурса восстановлена'),
    (7, DATEADD(HOUR,-12,GETDATE()), N'Перегрузка линии, повреждение изоляции', N'Авария устранена, подача ресурса восстановлена'),
    (11, DATEADD(HOUR,-20,GETDATE()), N'Механическое повреждение', N'Авария устранена, подача ресурса восстановлена'),
    (13, DATEADD(HOUR,-18,GETDATE()), N'Механическое повреждение', N'Авария устранена, подача ресурса восстановлена'),
    (15, DATEADD(HOUR,-3,GETDATE()), N'Перегрузка линии, повреждение изоляции', N'Авария устранена, подача ресурса восстановлена'),
    (18, DATEADD(HOUR,-14,GETDATE()), N'Нарушение кровельного покрытия', N'Авария устранена, подача ресурса восстановлена'),
    (19, DATEADD(HOUR,-2,GETDATE()), N'Износ трубопровода, образование свища', N'Авария устранена, подача ресурса восстановлена'),
    (20, DATEADD(HOUR,-9,GETDATE()), N'Износ трубопровода, образование свища', N'Авария устранена, подача ресурса восстановлена'),
    (22, DATEADD(HOUR,-65,GETDATE()), N'Завоздушивание стояка отопления', N'Авария устранена, подача ресурса восстановлена'),
    (24, DATEADD(HOUR,-5,GETDATE()), N'Завоздушивание стояка отопления', N'Авария устранена, подача ресурса восстановлена'),
    (25, DATEADD(HOUR,-3,GETDATE()), N'Завоздушивание стояка отопления', N'Авария устранена, подача ресурса восстановлена'),
    (29, DATEADD(HOUR,-21,GETDATE()), N'Засор канализационного выпуска', N'Авария устранена, подача ресурса восстановлена'),
    (31, DATEADD(HOUR,-45,GETDATE()), N'Поломка запорной арматуры', N'Авария устранена, подача ресурса восстановлена'),
    (32, DATEADD(HOUR,-15,GETDATE()), N'Перегрузка линии, повреждение изоляции', N'Авария устранена, подача ресурса восстановлена'),
    (33, DATEADD(HOUR,-33,GETDATE()), N'Завоздушивание стояка отопления', N'Авария устранена, подача ресурса восстановлена'),
    (35, DATEADD(HOUR,-23,GETDATE()), N'Выход из строя вводного автомата', N'Авария устранена, подача ресурса восстановлена'),
    (38, DATEADD(HOUR,-36,GETDATE()), N'Засор канализационного выпуска', N'Авария устранена, подача ресурса восстановлена');
INSERT INTO ActMaterial(id_act,id_material,quantity) VALUES
    (1, 3, 5),(1, 4, 1),(2, 3, 7),(2, 4, 1),(3, 8, 1),(4, 8, 1),(5, 3, 15),(5, 4, 1),(6, 6, 7),(7, 1, 1),(7, 5, 1),(8, 1, 1),(8, 5, 1),(9, 2, 2),(10, 2, 1),(11, 2, 2),(12, 7, 1),(13, 2, 2),(14, 3, 13),(14, 4, 1),(15, 2, 1),(16, 4, 1),(17, 7, 1);
GO

/* ---------- 6. Представление, процедуры, запросы ---------- */
-- Сводный список аварий с адресом, видом, срочностью, статусом и исполнителем
CREATE VIEW v_EmergencyOverview AS
SELECT e.id_emergency,
       e.created_at,
       h.street + N', д. ' + h.house_number
           + ISNULL(N', кв. ' + CAST(a.number AS NVARCHAR(10)), N'') AS address,
       e.place,
       t.name AS emergency_type,
       p.name AS priority,
       s.name AS status,
       e.deadline,
       ISNULL(res.full_name, N'не указан') AS resident,
       ex.full_name AS executor,
       e.id_executor,
       CASE WHEN e.deadline < GETDATE() AND e.id_status IN (1, 2, 3)
            THEN 1 ELSE 0 END AS is_overdue
FROM Emergency e
JOIN House h ON h.id_house = e.id_house
JOIN EmergencyType t ON t.id_type = e.id_type
JOIN Priority p ON p.id_priority = t.id_priority
JOIN Status s ON s.id_status = e.id_status
LEFT JOIN Resident res ON res.id_resident = e.id_resident
LEFT JOIN Apartment a ON a.id_apartment = res.id_apartment
LEFT JOIN Employee ex ON ex.id_employee = e.id_executor;
GO
-- Регистрация аварии: срок устранения считается по нормативу вида аварии
CREATE PROCEDURE usp_RegisterEmergency
    @id_house INT,
    @id_resident INT,
    @id_type INT,
    @place NVARCHAR(100),
    @description NVARCHAR(500),
    @id_dispatcher INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @hours INT =
        (SELECT normative_hours FROM EmergencyType WHERE id_type = @id_type);
    INSERT INTO Emergency(description, place, deadline, id_house, id_resident,
                          id_type, id_status, id_dispatcher)
    VALUES (@description, @place, DATEADD(HOUR, @hours, GETDATE()),
            @id_house, @id_resident, @id_type, 1, @id_dispatcher);
    SELECT SCOPE_IDENTITY() AS id_emergency;
END;
GO
-- Назначение исполнителя: статус «Назначена»
CREATE PROCEDURE usp_AssignExecutor
    @id_emergency INT,
    @id_executor INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Emergency
    SET id_executor = @id_executor, id_status = 2
    WHERE id_emergency = @id_emergency;
END;
GO
-- Примеры запросов
-- 1) Все аварии: SELECT * FROM v_EmergencyOverview ORDER BY created_at DESC;
-- 2) Просроченные аварии: SELECT * FROM v_EmergencyOverview WHERE is_overdue = 1;
-- 3) Количество аварий по статусам:
--    SELECT status, COUNT(*) AS cnt FROM v_EmergencyOverview GROUP BY status;
-- 4) Расход материалов по актам:
--    SELECT m.name, SUM(am.quantity) AS total FROM ActMaterial am
--    JOIN Material m ON m.id_material = am.id_material GROUP BY m.name;
