CREATE proc [dbo].[usp_productos_filtro_venta]--'LEJI'
@producto varchar(200)
as
set @producto=ISNULL(@producto,'')
select distinct top(10)
isnull(p.codproducto,'')as codproducto,
isnull(p.descripcionproductos+' Marca '+m.descripcionmarca+' '+p.concentracion+' '+u.descripcionunidadmedida+' '+convert(varchar(3),p.unidadesXcodunidad)+' -STOCK '+ convert(varchar(4),ad.stock)+'- '+p.codproducto ,' ')as producto
from productos p
inner join marcas m on p.codmarca=m.codmarca
inner join UnidadMedida u on p.codunidad=u.codunidad
inner join AlmacenDetalle ad on ad.codproducto+ad.codcategoria+ad.codmarca+ad.codunidad+ad.codlocal
								=p.codproducto+p.codcategoria+p.codmarca+p.codunidad+p.codlocal
inner join almacen a on a.codalmacen=ad.codalmacen

where 
p.descripcionproductos+' '+m.descripcionmarca+' '+p.concentracion+' '+u.descripcionunidadmedida+' '+convert(varchar(3),p.unidadesXcodunidad) like ('%'+@producto+'%')
and ad.stock>0 and a.estado='A'

GO

