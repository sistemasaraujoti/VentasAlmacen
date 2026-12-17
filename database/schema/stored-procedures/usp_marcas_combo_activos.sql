	CREATE proc [dbo].[usp_marcas_combo_activos]
			as
			select '0000'as codmarca, 'SELECCIONAR'as descripcionmarca
			UNION
			select codmarca, descripcionmarca from marcas

GO

