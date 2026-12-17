CREATE TABLE [dbo].[usuario_perfil] (
    [codperfil]  CHAR (2)     NOT NULL,
    [codmenu]    CHAR (3)     NOT NULL,
    [estado]     CHAR (1)     NULL,
    [codusuario] VARCHAR (20) NULL,
    [codlocal]   CHAR (2)     NULL,
    CONSTRAINT [pf_usuario_perfil] PRIMARY KEY CLUSTERED ([codperfil] ASC, [codmenu] ASC)
);


GO

