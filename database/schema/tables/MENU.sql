CREATE TABLE [dbo].[MENU] (
    [codmenu]    CHAR (3)     NOT NULL,
    [nombremenu] VARCHAR (30) NULL,
    [nivel]      CHAR (1)     NULL,
    [url]        VARCHAR (50) NULL,
    [codusuario] VARCHAR (20) NULL,
    [codlocal]   CHAR (2)     NULL,
    [fecreg]     DATETIME     NULL,
    [fecmod]     DATETIME     NULL,
    PRIMARY KEY CLUSTERED ([codmenu] ASC)
);


GO

