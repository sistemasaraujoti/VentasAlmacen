CREATE TABLE [dbo].[TipoPago] (
    [codtipopago]         CHAR (2)     NOT NULL,
    [descripcionTipoPago] VARCHAR (50) NULL,
    [estado]              CHAR (1)     NULL,
    [codlocal]            CHAR (2)     NULL,
    [fecreg]              DATETIME     NULL,
    [fecmod]              DATETIME     NULL,
    [codusuario]          VARCHAR (20) NULL,
    PRIMARY KEY CLUSTERED ([codtipopago] ASC)
);


GO

