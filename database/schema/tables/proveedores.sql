CREATE TABLE [dbo].[proveedores] (
    [codproveedor] VARCHAR (11)  NOT NULL,
    [razonsocial]  VARCHAR (100) NULL,
    [direccion]    VARCHAR (100) NULL,
    [ruc]          VARCHAR (11)  NULL,
    [telefono]     VARCHAR (10)  NULL,
    [paterno]      VARCHAR (50)  NULL,
    [materno]      VARCHAR (50)  NULL,
    [nombre]       VARCHAR (25)  NULL,
    [codpersona]   CHAR (2)      NULL,
    [codlocal]     CHAR (2)      NULL,
    [correo]       VARCHAR (50)  NULL,
    [codusuario]   VARCHAR (20)  NULL,
    [fecreg]       DATETIME      NULL,
    [fecmod]       DATETIME      NULL,
    PRIMARY KEY CLUSTERED ([codproveedor] ASC)
);


GO

