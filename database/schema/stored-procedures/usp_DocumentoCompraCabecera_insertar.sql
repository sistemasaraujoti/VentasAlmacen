  CREATE proc usp_DocumentoCompraCabecera_insertar
@codocumento char(2),
@numero_serie char(3),
@numero_documento char(8),
@codproveedor varchar(11),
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
insert into DocumentoCompraCabecera(codocumento ,numero_serie ,numero_documento ,codproveedor ,ruc ,importe ,subtotal ,igv ,igv_porcentaje ,codtipopago ,estado ,fec_emision,HoraEmision ,fec_reg ,codlocal ,codusuario )
 values
(@codocumento ,@numero_serie ,@numero_documento ,@codproveedor ,@ruc ,@importe ,@subtotal ,@igv ,@igv_porcentaje ,@codtipopago ,@estado ,@fec_emision,@HoraEmision ,@fec_reg ,@codlocal ,@codusuario )

GO

