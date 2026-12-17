CREATE proc usp_inventario_seleccionar_por_Fecha
@codinventario char(8)
as
select i.[codinventario], i.[codproducto],p.descripcionproductos,m.descripcionmarca,u.descripcionunidadmedida+' x '+convert(varchar(4), p.unidadesXcodunidad) as descripcionunidadmedida, i.[codcategoria], i.[codmarca], i.[codunidad], i.[codlocal], i.[stock],ISNULL(dc.cantindad,0)as entradas,ISNULL(dd.cantidad,0) as salidas, i.[codusuario], i.[fecreg], i.[fecmod] 
from Inventario i
left join DocumentoVentaDetalle dd
on i.codinventario+i.codproducto=convert(char(8),dd.fec_emision,112)+dd.codproducto
left join DocumentoCompraDetalle dc
on i.codinventario+i.codproducto=convert(char(8),dc.fec_emision,112)+dc.codproducto
inner join productos p
on i.codproducto=p.codproducto
inner join marcas m
on i.codmarca=m.codmarca
inner join UnidadMedida u
on i.codunidad=u.codunidad
where i.codinventario=@codinventario
order by i.codproducto

GO

