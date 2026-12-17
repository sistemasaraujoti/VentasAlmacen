create proc usp_productos_stock_carrito
@codproducto char(4)
as
select ad.[codalmacen], ad.[codproducto], ad.[codcategoria], ad.[codmarca], ad.[codunidad], ad.[codlocal],ad.[stock], ad.[preciocompra], ad.[precioventa], ad.[codusuario],ad.[fecreg], ad.[fecmod] from AlmacenDetalle ad
inner join almacen a
on a.codalmacen=ad.codalmacen
where a.estado='A'
and ad.codproducto=@codproducto

GO

