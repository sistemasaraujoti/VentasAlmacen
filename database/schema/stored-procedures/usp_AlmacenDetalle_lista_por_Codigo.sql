CREATE proc usp_AlmacenDetalle_lista_por_Codigo
@codalmacen char(2)
as
select a.codalmacen, a.codmarca,a.codunidad,a.codcategoria,a.codproducto, p.descripcionproductos, m.descripcionmarca,u.descripcionunidadmedida, c.descripcioncategoria,p.unidadesXcodunidad,a.stock,p.concentracion ,a.preciocompra, a.precioventa from AlmacenDetalle a
inner join productos p on a.codproducto=p.codproducto
inner join marcas m on a.codmarca=m.codmarca
inner join UnidadMedida u on a.codunidad=u.codunidad
inner join categorias c on a.codcategoria=c.codcategoria
where a.codalmacen=@codalmacen

GO

