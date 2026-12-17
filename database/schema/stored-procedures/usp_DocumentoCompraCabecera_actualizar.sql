
create proc usp_DocumentoCompraCabecera_actualizar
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
@fec_reg datetime,
@codlocal char(2),
@codusuario varchar(20)
 as
update DocumentoCompraCabecera set
codproveedor = ISNULL(@codproveedor , codproveedor),
ruc = ISNULL(@ruc , ruc),
importe = ISNULL(@importe , importe),
subtotal = ISNULL(@subtotal , subtotal),
igv = ISNULL(@igv , igv),
igv_porcentaje = ISNULL(@igv_porcentaje , igv_porcentaje),
codtipopago = ISNULL(@codtipopago , codtipopago),
estado = ISNULL(@estado , estado),
fec_emision = ISNULL(@fec_emision , fec_emision),
fec_reg = ISNULL(@fec_reg , fec_reg),
codusuario = ISNULL(@codusuario , codusuario)
where
codlocal = @codlocal and 
codocumento = @codocumento and 
numero_documento = @numero_documento and 
numero_serie = @numero_serie

GO

