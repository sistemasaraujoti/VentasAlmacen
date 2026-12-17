CREATE TABLE [dbo].[DocumentoCompraCabecera] (
    [codocumento]      CHAR (2)     NOT NULL,
    [numero_serie]     CHAR (3)     NOT NULL,
    [numero_documento] CHAR (8)     NOT NULL,
    [codproveedor]     VARCHAR (11) NOT NULL,
    [ruc]              VARCHAR (11) NULL,
    [importe]          MONEY        NULL,
    [subtotal]         MONEY        NULL,
    [igv]              MONEY        NULL,
    [igv_porcentaje]   DECIMAL (18) NULL,
    [codtipopago]      CHAR (2)     NULL,
    [estado]           CHAR (1)     NULL,
    [fec_emision]      DATETIME     NULL,
    [HoraEmision]      CHAR (8)     NULL,
    [fec_reg]          DATETIME     NULL,
    [codlocal]         CHAR (2)     NOT NULL,
    [codusuario]       VARCHAR (20) NULL,
    CONSTRAINT [pk_DocumentoCompraCabecera] PRIMARY KEY CLUSTERED ([codocumento] ASC, [numero_serie] ASC, [numero_documento] ASC, [codproveedor] ASC, [codlocal] ASC)
);


GO

