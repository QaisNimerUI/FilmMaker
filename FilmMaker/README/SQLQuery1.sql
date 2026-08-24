/* ============================================================
   FILM MAKER DATABASE
   PART 1: DATABASE FOUNDATION AND SHARED CONVENTIONS
   Database Engine: Microsoft SQL Server
   ============================================================ */
/* ============================================================
   1. CREATE THE DATABASE
   ============================================================ */

IF DB_ID(N'FilmMakerDb_Dev') IS NULL
BEGIN
    CREATE DATABASE FilmMakerDb_Dev;
END;
GO


/* ============================================================
   2. USE THE DATABASE
   ============================================================ */

USE FilmMakerDb_Dev;
GO


/* ============================================================
   3. CREATE THE MAIN APPLICATION SCHEMA
   ============================================================ */

IF NOT EXISTS
(
    SELECT 1
    FROM sys.schemas
    WHERE name = N'FilmMaker'
)
BEGIN
    EXEC(N'CREATE SCHEMA FilmMaker');
END;
GO

ALTER DATABASE [FilmMakerDb] 
MODIFY NAME = [FilmMakerDb_Dev];
GO



/*
Id              BIGINT
CreatedAt       DATETIME2(0)
CreatedBy       BIGINT NULL
UpdatedAt       DATETIME2(0) NULL
UpdatedBy       BIGINT NULL
IsActive        BIT
IsDeleted       BIT
DeletedAt       DATETIME2(0) NULL
DeletedBy       BIGINT NULL
*/


/*

/* Identifiers */
BIGINT

/* Short names, titles and codes */
NVARCHAR(100)
NVARCHAR(200)

/* Descriptions and detailed text */
NVARCHAR(500)
NVARCHAR(1000)
NVARCHAR(MAX)

/* Email addresses */
NVARCHAR(320)

/* Phone numbers */
NVARCHAR(30)

/* URLs and file paths */
NVARCHAR(1000)

/* Boolean values */
BIT

/* Dates without time */
DATE

/* Dates and timestamps */
DATETIME2(0)

/* Prices and financial amounts */
DECIMAL(18, 2)

/* Commission percentages and ratings */
DECIMAL(5, 2)

/* Latitude */
DECIMAL(9, 6)

/* Longitude */
DECIMAL(9, 6)
*/



