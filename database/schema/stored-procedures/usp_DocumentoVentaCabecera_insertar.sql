create proc [dbo].[usp_DocumentoVentaCabecera_insertar]
@codocumento char(2),
@numero_serie char(3),
@numero_documento char(8),
@codcliente varchar(11),
@ruc varchar(11),
@importe money,
@subtotal money,
@igv money,
@igv_porcentaje decimal,
@codtipopago char(2),
@estado char(1),
@fec_emision datetime,
@HoraEmision char(8),
@fec_reg datetime,
@codlocal char(2),
@codusuario varchar(20)
 as
insert into DocumentoVentaCabecera(codocumento ,numero_serie ,numero_documento ,codcliente ,ruc ,importe ,subtotal ,igv ,igv_porcentaje ,codtipopago ,estado ,fec_emision,HoraEmision ,fec_reg ,codlocal ,codusuario )
 values
(@codocumento ,@numero_serie ,@numero_documento ,@codcliente ,@ruc ,@importe ,@subtotal ,@igv ,@igv_porcentaje ,@codtipopago ,@estado ,@fec_emision,@HoraEmision ,@fec_reg ,@codlocal ,@codusuario )

GO

