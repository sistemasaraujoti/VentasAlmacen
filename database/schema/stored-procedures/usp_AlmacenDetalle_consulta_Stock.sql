create proc usp_AlmacenDetalle_consulta_Stock
@codproduto char(4)
as
select ad.* from AlmacenDetalle ad
inner join almacen a on ad.codalmacen=a.codalmacen
and a.estado='A' and ad.stock>0
where ad.codproducto=@codproduto

GO

