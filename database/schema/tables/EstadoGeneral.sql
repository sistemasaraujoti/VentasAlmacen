CREATE TABLE [dbo].[EstadoGeneral] (
    [codestado]   CHAR (1)     NOT NULL,
    [nombrestado] VARCHAR (20) NULL,
    [codlocal]    CHAR (2)     NULL,
    [codusuario]  VARCHAR (20) NULL,
    [fecreg]      DATETIME     NULL,
    PRIMARY KEY CLUSTERED ([codestado] ASC)
);


GO

