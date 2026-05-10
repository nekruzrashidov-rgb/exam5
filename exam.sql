create table Students(
Id serial primary key,
FirstName text not null,
LastName text not null,
Phone text,
Email text,
CreatedDate timestamp default now()
);


create table Groups(
Id serial primary key,
Name text not null,
StartDate timestamp,
EndDate timestamp,
CreatedDate timestamp default now()
);


create table StudentGroups(
Id serial primary key,
StudentId int references Students(Id),
GroupId int references Groups(Id),	
JoinedDate timestamp
);


create table TimeTable(
Id serial primary key,
DayOfWeek int,
FromTime time,
ToTime time,
CreatedDate timestamp default now(),
UpdatedDate timestamp default now(),
GroupId int references Groups(Id) 
);

create table ProgressBook(
Id serial primary key,
Grade int,
StudentId int references Students(Id),
IsAttended bool,
Date timestamp default now(),
GroupId int references Groups(Id),
Notes text,
LateMinutes int
);



INSERT INTO Students (FirstName, LastName, Phone, Email, CreatedDate) VALUES 
('Абдулло', 'Иброҳимов', '+992901111111', 'abdullo@gmail.com', NOW()),
('Мавҷуда', 'Раҳмонова', '+992902222222', 'mavjuda@gmail.com', NOW()),
('Фирдавс', 'Аҳмадов', '+992903333333', 'firdavs@gmail.com', NOW()),
('Сафина', 'Каримова', '+992904444444', 'safina@gmail.com', NOW()),
('Рустам', 'Шарифов', '+992905555555', 'rustam@gmail.com', NOW()),
('Заррина', 'Назарова', '+992906666666', 'zarrina@gmail.com', NOW()),
('Бахтиёр', 'Саидов', '+992907777777', 'bakhtiyor@gmail.com', NOW()),
('Гулноз', 'Абдуллоева', '+992908888888', 'gulnoz@gmail.com', NOW()),
('Ҷамшед', 'Кенҷаев', '+992909999999', 'jamshed@gmail.com', NOW()),
('Нилуфар', 'Мирзоева', '+992910000000', 'nilufar@gmail.com', NOW());

select * from students



INSERT INTO Groups (Name, StartDate, EndDate, CreatedDate) VALUES 
('C# Backend Development', '2026-05-01', '2026-08-30', NOW()),
('Frontend React & Next.js', '2026-05-05', '2026-09-05', NOW()),
('Python Data Science', '2026-05-10', '2026-08-10', NOW()),
('Java Spring Boot', '2026-06-01', '2026-10-01', NOW()),
('Mobile Flutter', '2026-05-15', '2026-09-15', NOW()),
('UI/UX Design (Figma)', '2026-05-20', '2026-08-20', NOW()),
('Database & SQL Expert', '2026-06-05', '2026-09-05', NOW()),
('DevOps & Docker', '2026-06-10', '2026-10-10', NOW()),
('Cyber Security Basic', '2026-05-25', '2026-08-25', NOW()),
('AI & Machine Learning', '2026-07-01', '2026-11-01', NOW());



INSERT INTO StudentGroups (StudentId, GroupId, JoinedDate) VALUES 
(2, 1, NOW()),
(3, 2, NOW()),  
(4, 2, NOW()),
(5, 3, NOW()),  
(6, 3, NOW()),
(7, 4, NOW()),  
(8, 5, NOW()),  
(9, 1, NOW()),  
(10, 2, NOW()); 


insert into TimeTable (DayOfWeek, FromTime, ToTime, GroupId) values
(1, '09:00', '10:30', 1),
(1, '11:00', '12:30', 2),
(2, '09:00', '10:30', 1),
(2, '13:00', '14:30', 3),
(3, '10:00', '11:30', 2),
(3, '14:00', '15:30', 1),
(4, '09:00', '10:30', 3),
(4, '11:00', '12:30', 2),
(5, '10:00', '11:30', 1),
(5, '13:00', '14:30', 3);


insert into ProgressBook (Grade, StudentId, IsAttended, Date, GroupId, Notes, LateMinutes) values
(85, 4, true, '2026-05-10 09:00:00', 1, 'Хуб', 0),
(90, 2, true, '2026-05-10 09:00:00', 1, 'Аъло', 0),
(75, 3, true, '2026-05-10 09:00:00', 1, 'Қонеъ', 5),
(88, 4, true, '2026-05-10 11:00:00', 2, 'Хуб', 0),
(92, 5, true, '2026-05-10 11:00:00', 2, 'Аъло', 0),
(0, 6, false, '2026-05-10 11:00:00', 2, 'Наомад', 0),
(78, 7, true, '2026-05-11 10:00:00', 3, 'Хуб', 2),
(82, 8, true, '2026-05-11 10:00:00', 3, 'Хуб', 0),
(95, 9, true, '2026-05-11 10:00:00', 3, 'Аъло', 0),
(68, 10, true, '2026-05-11 10:00:00', 3, 'Бояд беҳтар шавад', 10);

