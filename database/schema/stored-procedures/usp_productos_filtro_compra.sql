CREATE proc usp_productos_filtro_compra
@producto varchar(200)
as
set @producto=ISNULL(@producto,'')
select distinct top(10)
isnull(p.codproducto,'')as codproducto,
isnull(p.descripcionproductos+' Marca '+m.descripcionmarca+' '+p.concentracion+' '+u.descripcionunidadmedida+' '+convert(varchar(3),p.unidadesXcodunidad)+' '+p.codproducto ,' ')as producto
from productos p
inner join marcas m on p.codmarca=m.codmarca
inner join UnidadMedida u on p.codunidad=u.codunidad
where 
p.descripcionproductos+' '+m.descripcionmarca+' '+p.concentracion+' '+u.descripcionunidadmedida+' '+convert(varchar(3),p.unidadesXcodunidad) like ('%'+@producto+'%')

GO

