CREATE proc [dbo].[usp_productos_buscar_por_codigo_agregar_carrito]
@codproducto varchar(20)
as

select p.codproducto,isnull(p.codbarras,'')as codbarras, isnull(p.descripcionproductos+' Marca '+m.descripcionmarca+' '+p.concentracion+' '+u.descripcionunidadmedida+' '+convert(varchar(3),p.unidadesXcodunidad) ,' ')as producto,
m.descripcionmarca, p.preciocompra, m.codmarca,u.codunidad,c.codcategoria

from productos p
inner join marcas m on p.codmarca=m.codmarca
inner join UnidadMedida u on p.codunidad=u.codunidad
inner join categorias c on p.codcategoria=c.codcategoria
where p.codbarras=@codproducto or p.codproducto=@codproducto

GO

