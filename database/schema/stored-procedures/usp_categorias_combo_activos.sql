
			create proc usp_categorias_combo_activos
			as
			select '000'as codcategoria, 'SELECCIONAR'as descripcioncategoria
			union
			select codcategoria, descripcioncategoria from categorias where estado='A'

GO

