CREATE TABLE [dbo].[USUARIO_MENU] (
    [codmenu]    CHAR (3)     NOT NULL,
    [codusuario] VARCHAR (20) NOT NULL,
    [codlocal]   CHAR (2)     NOT NULL,
    [estado]     CHAR (1)     NULL,
    [usuario]    VARCHAR (20) NULL,
    [fecreg]     DATETIME     NULL,
    CONSTRAINT [pk_usuario_menu] PRIMARY KEY CLUSTERED ([codmenu] ASC, [codusuario] ASC, [codlocal] ASC)
);


GO

