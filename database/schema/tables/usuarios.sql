CREATE TABLE [dbo].[usuarios] (
    [codusuario] VARCHAR (20)  NOT NULL,
    [codperfil]  CHAR (2)      NULL,
    [codlocal]   CHAR (2)      NULL,
    [apellidos]  VARCHAR (100) NULL,
    [nombres]    VARCHAR (100) NULL,
    [genero]     CHAR (1)      NULL,
    [estado]     CHAR (1)      NULL,
    [clave]      VARCHAR (20)  NULL,
    [fereg]      DATETIME      NULL,
    [fecmod]     DATETIME      NULL,
    PRIMARY KEY CLUSTERED ([codusuario] ASC)
);


GO

