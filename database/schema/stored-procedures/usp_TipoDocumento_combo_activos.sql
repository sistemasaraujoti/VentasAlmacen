		CREATE proc [dbo].[usp_TipoDocumento_combo_activos]
			as
			select '00'as codocumento, 'SELECCIONAR'as descripcionDocumento
			union
			select codocumento, descripcionDocumento from TipoDocumento where estado='A'

GO

