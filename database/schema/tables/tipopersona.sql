CREATE TABLE [dbo].[tipopersona] (
    [codpersona]         CHAR (2)     NOT NULL,
    [descripcionpersona] VARCHAR (30) NULL,
    [codlocal]           CHAR (2)     NULL,
    [codusuario]         VARCHAR (20) NULL,
    [fecreg]             DATETIME     NULL,
    [fecmod]             DATETIME     NULL,
    PRIMARY KEY CLUSTERED ([codpersona] ASC)
);


GO

