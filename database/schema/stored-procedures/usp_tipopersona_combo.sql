create proc usp_tipopersona_combo
			as
			select '00'as codpersona, 'SELECCIONAR'AS descripcionpersona
			union
			select codpersona, descripcionpersona from tipopersona

GO

