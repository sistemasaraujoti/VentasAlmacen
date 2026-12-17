CREATE proc usp_productos_lista
as
select p.codproducto,p.descripcionproductos, m.descripcionmarca,u.descripcionunidadmedida,p.estado, p.unidadesXcodunidad, p.concentracion,p.stockminimo,p.stockmaximo,p.preciocompra,p.precioventa
,p.codbarras ,p.codmarca,p.codcategoria,p.codunidad, p.codlocal, convert(char(10), p.fecreg,103)as xfecreg, convert(char(10),p.fecmod,103)as xfecmod
from productos p
inner join marcas m on p.codmarca=m.codmarca
inner join UnidadMedida u on p.codunidad=u.codunidad

GO

