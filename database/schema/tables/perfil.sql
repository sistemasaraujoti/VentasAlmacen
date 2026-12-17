CREATE TABLE [dbo].[perfil] (
    [codperfil]         CHAR (2)     NOT NULL,
    [descripcionperfil] VARCHAR (50) NULL,
    [codusuario]        VARCHAR (20) NULL,
    [codlocal]          CHAR (2)     NULL,
    [estado]            CHAR (1)     NULL,
    [fecreg]            DATETIME     NULL,
    [fecmod]            DATETIME     NULL,
    PRIMARY KEY CLUSTERED ([codperfil] ASC)
);


GO

