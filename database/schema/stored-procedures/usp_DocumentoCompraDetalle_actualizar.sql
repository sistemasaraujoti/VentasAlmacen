create proc usp_DocumentoCompraDetalle_actualizar
@codocumento char(2),
@numero_serie char(3),
@numero_documento char(8),
@codbarras varchar(20),
@codmarca char(4),
@codcategoria char(3),
@codunidad char(2),
@codproducto char(4),
@cantindad int,
@preciocompra money,
@fec_emision datetime,
@fec_reg datetime,
@codlocal char(2),
@codusuario varchar(20)
 as
update DocumentoCompraDetalle set
codbarras = ISNULL(@codbarras , codbarras),
codmarca = ISNULL(@codmarca , codmarca),
codcategoria = ISNULL(@codcategoria , codcategoria),
codunidad = ISNULL(@codunidad , codunidad),
codproducto = ISNULL(@codproducto , codproducto),
cantindad = ISNULL(@cantindad , cantindad),
preciocompra = ISNULL(@preciocompra , preciocompra),
fec_emision = ISNULL(@fec_emision , fec_emision),
fec_reg = ISNULL(@fec_reg , fec_reg),
codusuario = ISNULL(@codusuario , codusuario)
where
codlocal = @codlocal and 
codocumento = @codocumento and 
numero_documento = @numero_documento and 
numero_serie = @numero_serie

GO

