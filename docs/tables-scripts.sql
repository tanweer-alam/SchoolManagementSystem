--create table Expense
--(
--	ExpenseId int primary key identity(1,1),
--	ClassId int foreign key references Class(ClassId),
--	SubjectId int foreign key references Subject(SubjectId) null,
--	ChargeAmount int null
--)

--create table Exam
--(
--	ExamId int primary key identity(1,1),
--	ClassId int foreign key references Class(ClassId),
--	SubjectId int foreign key references Subject(SubjectId) null,
--	StudentId int foreign key references Student(StudentId) null,
--	MarksObtained int null,
--	OutOfMarks int null,
--	ExamDate datetime null
--)

--create table Fees
--(
--	Id int primary key identity(1,1),
--	ClassId int foreign key references Class(ClassId),
--	FeesAmount int null
--)

--create table StudentAttendence
--(
--	Id int primary key identity(1,1),
--	ClassId int foreign key references Class(ClassId) null,
--	SubjectId int foreign key references Subject(SubjectId) null,
--	StudentId int foreign key references Student(StudentId) null,
--	RollNo nvarchar(50) null,
--	Status bit null,
--	Date datetime null
--)

--create table TeacherAttendence
--(
--	Id int primary key identity(1,1),
--	TeacherId int foreign key references Teacher(TeacherId),
--	Status bit null,
--	Date datetime null
--)

--create table TeacherSubjectMapping
--(
--	Id int primary key identity(1,1),
--	ClassId int foreign key references Class(ClassId),
--	TeacherId int foreign key references Teacher(TeacherId),
--	SubjectId int foreign key references Subject(SubjectId)
--)

--create table Teacher
--(
--	TeacherId int primary key identity(1,1),
--	Name nvarchar(50),
--	DOB datetime null,
--	Gender nvarchar(50) null,
--	Mobile bigint null,
--	Address nvarchar(max) null,
--	Email nvarchar(50) null,
--	Password nvarchar(max) null
--)

--create table Subject
--(
--	SubjectId int primary key identity(1,1),
--	SubjectName nvarchar(50),
--	ClassId int foreign key references Class(ClassId)
--)

--create table Class
--(
--	ClassId int primary key identity(1,1),
--	ClassName nvarchar(50)
--)

--create table Roles
--(
--	RoleId uniqueidentifier primary key,
--	RoleName nvarchar(50)
--)

--create table Users
--(
--	UserId uniqueidentifier primary key,
--	UserName nvarchar(50),
--	PasswordHash nvarchar(max),
--	Email nvarchar(100),
--	RoleId uniqueIdentifier foreign key references Roles(RoleId),
--	CreateDate datetime
--);

