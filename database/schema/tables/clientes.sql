CREATE TABLE [dbo].[clientes] (
    [cod_cliente]    CHAR (11)     NOT NULL,
    [ruc]            CHAR (11)     NULL,
    [paterno]        VARCHAR (20)  NULL,
    [materno]        VARCHAR (20)  NULL,
    [nombres]        VARCHAR (20)  NULL,
    [razonsocial]    VARCHAR (100) NULL,
    [telefono]       VARCHAR (7)   NULL,
    [celular]        VARCHAR (9)   NULL,
    [codtipopersona] CHAR (3)      NULL,
    [DNI]            CHAR (9)      NULL,
    [domicilio]      VARCHAR (150) NULL,
    [email]          VARCHAR (50)  NULL,
    [fecreg]         DATETIME      NULL,
    [fecmod]         DATETIME      NULL,
    [codlocal]       CHAR (2)      NULL,
    [codusuario]     VARCHAR (20)  NULL,
    CONSTRAINT [pk_clientes] PRIMARY KEY CLUSTERED ([cod_cliente] ASC)
);


GO

