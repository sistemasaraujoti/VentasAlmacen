CREATE proc usp_EstadoGeneral_combo
as
select '0'as codestado, 'SELECCIONAR'as nombrestado
union
select codestado, nombrestado from EstadoGeneral

GO

