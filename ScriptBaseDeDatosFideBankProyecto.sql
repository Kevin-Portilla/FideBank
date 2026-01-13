CREATE DATABASE FideBank
GO
USE FideBank;
GO
CREATE TABLE Personas(
	IdPersona int identity primary key not null,
	IdentificacionPersona varchar (30) not null,
	TipoIdentificacion int not null, /*(1 – Física, 2 – Jurídica)*/
	NombrePersona varchar (100) not null,
	PrimerApellidoPersona varchar (100) null,
	SegundoApellidoPersona varchar (100) null,
	Telefono varchar (20) not null,
	CorreoElectronico varchar (200) not null,
	Direccion varchar (500) not null,
	EstadoDeRiesgo int not null,  /*(0 – Sin análisis, 1- Bajo, 2 – Medio, 3 – Alto, 4 - Critico)*/
	FechaDeRegistro Datetime not null,
	FechaDeModificacion Datetime null,
	Estado bit not null  /*(1 – Activo, 0 – Inactivo)*/
);
GO
CREATE TABLE Actividades_Financieras(
	IdActividadFinanciera int identity primary key not null,
	NombreActividadFinanciera varchar (30) not null,
	DescripcionActividadFinanciera varchar (150) not null,
	NivelDeRiesgo int not null,  /*(1 – Bajo, 2 – Medio, 3 – Alto)*/
	FechaDeRegistro DateTime not null,
	FechaDeModificacion DateTime null,
	Estado bit  /*(1 – Activo, 0 – Inactivo)*/
);
GO
CREATE TABLE Actividades_Persona(
	IdActividadPersona int identity primary key not null,
	IdActividadFinanciera int not null,  /*llave foránea de la tabla Actividad_Financiera*/
	IdPersona int not null,  /*llave foránea de la tabla Persona*/
	FechaDeRegistro Datetime not null,
	FechaDeModificacion Datetime null,
	Estado bit not null,  /*(1 – activo, 0 – Eliminado)*/
);
GO
CREATE TABLE ArchivosDeAnalisis(
	IdArchivo int identity primary key not null,
	Nombre varchar (10) not null,
	TextoDelArchivo varchar (max) not null,
	Fuente varchar (2000) not null,
	FechaDeRegistro Datetime not null
);
GO
CREATE TABLE Bitacora(
	IdEvento int identity primary key,
	TablaDeEvento varchar (20) not null,
	TipoDeEvento varchar(20) not null,
	FechaDeEvento Datetime not null,
	DescripcionDeEvento varchar (max) not null,
	StackTrace varchar (max) not null,
	DatosAnteriores varchar (max) null,
	DatosPosteriores varchar (max) null
);
GO
ALTER TABLE Actividades_Persona
ADD CONSTRAINT FK_ActFinanciera
FOREIGN KEY (IdActividadFinanciera)
REFERENCES Actividades_Financieras(IdActividadFinanciera);
GO
ALTER TABLE Actividades_Persona
ADD CONSTRAINT FK_Persona
FOREIGN KEY (IdPersona)
REFERENCES Personas(IdPersona);

INSERT INTO [dbo].[Personas]
           ([IdentificacionPersona]
           ,[TipoIdentificacion]
           ,[NombrePersona]
           ,[PrimerApellidoPersona]
           ,[SegundoApellidoPersona]
           ,[Telefono]
           ,[CorreoElectronico]
           ,[Direccion]
           ,[EstadoDeRiesgo]
           ,[FechaDeRegistro]
           ,[FechaDeModificacion]
           ,[Estado])
VALUES
           ('111118888'
           ,1
           ,'Kevin'
           ,'Portilla'
           ,'Morales'
           ,'87155586'
           ,'kevinp11@gmail.com'
           ,'Cartago'
           ,2
           ,'2025-10-16'
           ,NULL
           ,1);
GO

CREATE TABLE PalabrasClaves (
    IdPalabra int identity (1,1) not null,
    Palabra varchar(30) not null,
    Orden int not null,
	FechaDeRegistro datetime not null,
	FechaDeModificacion datetime,
    Estado bit
);

GO

CREATE TABLE Analisis_Persona(
    IdAnalisis int identity (1,1) not null,
    IdPersona varchar(30) not null,
    NivelDeRiesgoGenerado int not null, /*(1 – Bajo, 2 – Medio, 3 – Alto, 4 - Crítico)*/
	TotalDePalabrasClaveEncontradas int not null, /*(Sumatoria de la cantidad de palabras totales encontradas, se pueden repetir si se encuentran en noticias distintas)*/
	CantidadDeArchivosEmparejados int not null,
    FechaDeAnalisis datetime not null,
	Comentario varchar(100) not null
);

GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetRoles](
	[Id] [nvarchar](128) NOT NULL,
	[Name] [nvarchar](256) NOT NULL,
CONSTRAINT [PK_dbo.AspNetRoles] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/** Object:  Table [dbo].[AspNetUserClaims]    Script Date: 12/11/2024 13:29:30 **/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetUserClaims](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[UserId] [nvarchar](128) NOT NULL,
	[ClaimType] [nvarchar](max) NULL,
	[ClaimValue] [nvarchar](max) NULL,
CONSTRAINT [PK_dbo.AspNetUserClaims] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/** Object:  Table [dbo].[AspNetUserLogins]    Script Date: 12/11/2024 13:29:30 **/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetUserLogins](
	[LoginProvider] [nvarchar](128) NOT NULL,
	[ProviderKey] [nvarchar](128) NOT NULL,
	[UserId] [nvarchar](128) NOT NULL,
CONSTRAINT [PK_dbo.AspNetUserLogins] PRIMARY KEY CLUSTERED 
(
	[LoginProvider] ASC,
	[ProviderKey] ASC,
	[UserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/** Object:  Table [dbo].[AspNetUserRoles]    Script Date: 12/11/2024 13:29:30 **/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetUserRoles](
	[UserId] [nvarchar](128) NOT NULL,
	[RoleId] [nvarchar](128) NOT NULL,
CONSTRAINT [PK_dbo.AspNetUserRoles] PRIMARY KEY CLUSTERED 
(
	[UserId] ASC,
	[RoleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/** Object:  Table [dbo].[AspNetUsers]    Script Date: 12/11/2024 13:29:30 **/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetUsers](
	[Id] [nvarchar](128) NOT NULL,
	[Email] [nvarchar](256) NULL,
	[EmailConfirmed] [bit] NOT NULL,
	[PasswordHash] [nvarchar](max) NULL,
	[SecurityStamp] [nvarchar](max) NULL,
	[PhoneNumber] [nvarchar](max) NULL,
	[PhoneNumberConfirmed] [bit] NOT NULL,
	[TwoFactorEnabled] [bit] NOT NULL,
	[LockoutEndDateUtc] [datetime] NULL,
	[LockoutEnabled] [bit] NOT NULL,
	[AccessFailedCount] [int] NOT NULL,
	[UserName] [nvarchar](256) NOT NULL,
CONSTRAINT [PK_dbo.AspNetUsers] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
ALTER TABLE [dbo].[AspNetUserClaims]  WITH CHECK ADD  CONSTRAINT [FK_dbo.AspNetUserClaims_dbo.AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[AspNetUsers] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetUserClaims] CHECK CONSTRAINT [FK_dbo.AspNetUserClaims_dbo.AspNetUsers_UserId]
GO
ALTER TABLE [dbo].[AspNetUserLogins]  WITH CHECK ADD  CONSTRAINT [FK_dbo.AspNetUserLogins_dbo.AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[AspNetUsers] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetUserLogins] CHECK CONSTRAINT [FK_dbo.AspNetUserLogins_dbo.AspNetUsers_UserId]
GO
ALTER TABLE [dbo].[AspNetUserRoles]  WITH CHECK ADD  CONSTRAINT [FK_dbo.AspNetUserRoles_dbo.AspNetRoles_RoleId] FOREIGN KEY([RoleId])
REFERENCES [dbo].[AspNetRoles] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetUserRoles] CHECK CONSTRAINT [FK_dbo.AspNetUserRoles_dbo.AspNetRoles_RoleId]
GO
ALTER TABLE [dbo].[AspNetUserRoles]  WITH CHECK ADD  CONSTRAINT [FK_dbo.AspNetUserRoles_dbo.AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[AspNetUsers] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetUserRoles] CHECK CONSTRAINT [FK_dbo.AspNetUserRoles_dbo.AspNetUsers_UserId]

INSERT INTO AspNetRoles (Id, Name) values (NEWID(),'Administrador')
INSERT INTO AspNetRoles (Id, Name) values (NEWID(), 'Analista')

select * from dbo.AspNetUserRoles

GO