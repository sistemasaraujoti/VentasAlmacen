CREATE TABLE [dbo].[empresa] (
    [RazonSocial] VARCHAR (150) NULL,
    [ruc]         CHAR (11)     NOT NULL,
    [telefono]    VARCHAR (20)  NULL,
    [celular]     VARCHAR (9)   NULL,
    [correo]      VARCHAR (100) NULL,
    [direccion]   VARCHAR (MAX) NULL,
    PRIMARY KEY CLUSTERED ([ruc] ASC)
);


GO

