CREATE proc usp_UnidadMedida_combo_activos
as
select'00'as codunidad,'SELECCIONAR' as descripcionunidadmedida
union
select codunidad,descripcionunidadmedida from UnidadMedida where estado='A'

GO

