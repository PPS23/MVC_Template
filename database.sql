CREATE DATABASE MVCTemplateDB
USE MVCTemplateDB

CREATE TABLE Users(
	Id INT PRIMARY KEY IDENTITY,
	Name VARCHAR(50) NOT NULL,
	LastName VARCHAR(50) NOT NULL,
	Email VARCHAR(50) NOT NULL,
	Password VARCHAR(100) NOT NULL,
	IsActive BIT NOT NULL
);



CREATE PROCEDURE spGetLoginByEmailAndPassword
	@Email VARCHAR(50),
	@Password VARCHAR(100)
AS
BEGIN
	SELECT 
		Email,
		Name + ' ' + LastName AS [FullName],
		IsActive
	FROM dbo.Users
	WHERE
		Email = @Email
		AND Password = @Password
END

CREATE PROCEDURE spAddUser
	@Name VARCHAR(50),
	@LastName VARCHAR(50),
	@Email VARCHAR(50),
	@Password VARCHAR(100)
AS
BEGIN
	INSERT INTO dbo.Users VALUES(@Name,@LastName,@Email,@Password,1)
END

CREATE PROCEDURE spDeleteUserById
	@Id INT
AS
BEGIN
	IF EXISTS(SELECT Id FROM dbo.Users WHERE Id=@Id)
	BEGIN
		DELETE FROM dbo.Users WHERE Id=@Id
	END
END

CREATE PROCEDURE spUpdateUser
	@Id INT,
	@Name VARCHAR(50),
	@LastName VARCHAR(50),
	@Email VARCHAR(50),
	@Password VARCHAR(100),
	@IsActive BIT
AS
BEGIN
	UPDATE dbo.Users SET
		Name=@Name,
		LastName=@LastName,
		Email=@Email,
		Password=@Password,
		IsActive=@IsActive
	WHERE
		Id=@Id
END

CREATE PROCEDURE spGetAllUsers
AS
BEGIN
	SELECT Id, Name, LastName, Email, Password, IsActive
	FROM dbo.Users
END

CREATE PROCEDURE spGetUserById
	@Id INT
AS
BEGIN
	SELECT Id, Name, LastName, Email, Password, IsActive
	FROM dbo.Users
	WHERE
		Id=@Id
END

CREATE PROCEDURE spGetUserByEmail
	@Email INT
AS
BEGIN
	SELECT Id, Name, LastName, Email, Password, IsActive
	FROM dbo.Users
	WHERE
		Email=@Email
END

CREATE PROCEDURE spUpdateUserIsActive
	@Id INT,
	@IsActive BIT
AS
BEGIN
	UPDATE dbo.Users SET	
		IsActive = @IsActive
	WHERE
		Id = @Id
END

CREATE PROCEDURE spSearchUserByFilter
	@Filter VARCHAR(50)
AS
BEGIN
	SELECT * FROM dbo.Users
	WHERE
		Name LIKE '%'+@Filter+'%'
		OR LastName LIKE '%'+@Filter+'%'
		OR Email  LIKE '%'+@Filter+'%'
END

CREATE PROCEDURE sp_GetPagedUsers
    @Page INT,
    @PageSize INT
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH Paginated AS
    (
        SELECT 
			Id,
			Name,
			LastName,
			Email,
			Password,
			IsActive,
            ROW_NUMBER() OVER (ORDER BY Id ASC) AS RowNum
        FROM dbo.Users
    )
    SELECT 
        Id,
        Name,
		LastName,
		Email,
		Password,
		IsActive,
        (SELECT COUNT(*) FROM dbo.Users) AS TotalItems
    FROM Paginated
    WHERE RowNum BETWEEN ((@Page - 1) * @PageSize) + 1 
                      AND (@Page * @PageSize);
END

--Fake data
INSERT INTO Users VALUES('Walter','White','walterwhite@outlook.com','321456',1)
INSERT INTO Users VALUES('Hank','Schreder','hschreder@outlook.com','147523',1)
INSERT INTO Users VALUES('Jimmy','McGill','jimmymc@outlook.com','651327',1)
INSERT INTO Users VALUES('Jane','Margolis','jane_@outlook.com','951473',1)
INSERT INTO Users VALUES('Jesse','Pinkman','jpinkman@outlook.com','741258',1)
INSERT INTO Users VALUES('Gustavo','Fring','pollos_hermanos@polloshermanos.com','123456',1)
INSERT INTO Users VALUES('Mike','Ehrmantraut','mikehrmantraut@hotmail.com','123456',1)
INSERT INTO Users VALUES('Skyler','White','swhite@outlook.com','789514',1)
INSERT INTO Users VALUES('Ted','Beneke','ted_beneke@benekecompany.com','654123',1)
INSERT INTO Users VALUES('Marie','Schreder','marie_schreder@outlook.com','985214',1)
INSERT INTO Users VALUES('Steven','Gomez','steveg_@outlook.com','632178',1)
INSERT INTO Users VALUES('Tyrus','Kitt','tkitt@outlook.com','963147',1)
INSERT INTO Users VALUES('Tuco','Salamanca','tuco_salamanca@outlook.com','852147',1)
INSERT INTO Users VALUES('Todd','Alquist','tod@outlook.com','654128',1)
INSERT INTO Users VALUES('George','Merkert','george_m@outlook.com','362147',1)
INSERT INTO Users VALUES('Chuck','McGill','chuck_mcguill@hhm.com','123456',1)
INSERT INTO Users VALUES('Howard','Hamlin','howard_hamlin@hhm.com','654321',1)
INSERT INTO Users VALUES('Ignacio','Varga','nachovarga@outloo.com','777420',1)
INSERT INTO Users VALUES('Kim','Wexler','kim_wex@outlook.com','985142',1)
INSERT INTO Users VALUES('Betsy','Kettleman','betsy@outlook.com','365417',1)
INSERT INTO Users VALUES('Hector','Salamanca','hector_salamanca@hotmail.com','123456',1)
INSERT INTO Users VALUES('Erin','Brill','erin_brill@outlook.com','985147',1)
INSERT INTO Users VALUES('Huell','Babineaux','huell_babi@hotmail.com','123456',1)
INSERT INTO Users VALUES('Bill','Oakley','bill_oakley@hotmail.com','123456',1)
INSERT INTO Users VALUES('Paige','Novick','paige_novick@outlook.com','851394',1)
INSERT INTO Users VALUES('Gale','Boetticher','galeb@hotmail.com','631428',1)
INSERT INTO Users VALUES('Eduardo','Salamanca','lalo_salamanca@hotmail.com','123456',1)