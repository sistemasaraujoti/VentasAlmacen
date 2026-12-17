CREATE TABLE [dbo].[UnidadMedida] (
    [codunidad]               CHAR (2)     NOT NULL,
    [descripcionunidadmedida] VARCHAR (50) NULL,
    [codlocal]                CHAR (2)     NULL,
    [estado]                  CHAR (1)     NULL,
    [codusuario]              VARCHAR (20) NULL,
    [fecreg]                  DATETIME     NULL,
    [fecmod]                  DATETIME     NULL,
    PRIMARY KEY CLUSTERED ([codunidad] ASC)
);


GO

