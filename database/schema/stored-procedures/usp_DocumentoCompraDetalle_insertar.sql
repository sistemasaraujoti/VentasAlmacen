CREATE proc usp_DocumentoCompraDetalle_insertar
@codocumento char(2),
@numero_serie char(3),
@numero_documento char(8),
@indice varchar(4),
@codproveedor varchar(11),
@codbarras varchar(20),
@codmarca char(4),
@codcategoria char(3),
@codunidad char(2),
@codproducto char(4),
@cantindad int,
@preciocompra money,
@fec_emision datetime,
@HoraEmision char(8),
@fec_reg datetime,
@codlocal char(2),
@codusuario varchar(20)
 as
insert into DocumentoCompraDetalle(codocumento ,numero_serie ,numero_documento ,indice,codproveedor, codbarras ,codmarca ,codcategoria ,codunidad ,codproducto ,cantindad ,preciocompra ,fec_emision,HoraEmision ,fec_reg ,codlocal ,codusuario )
 values
				(@codocumento ,@numero_serie ,@numero_documento,@indice,@codproveedor ,@codbarras ,@codmarca ,@codcategoria ,@codunidad ,@codproducto ,@cantindad ,@preciocompra ,@fec_emision,@HoraEmision ,@fec_reg ,@codlocal ,@codusuario )

GO

