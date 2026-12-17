CREATE proc usp_sedes_combo
as
select '00'as codigo, 'SELECCIONAR SEDE'AS sede
union
select codigo, sede from sedes where estado='A'

GO

