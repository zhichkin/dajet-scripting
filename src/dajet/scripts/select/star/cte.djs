
PRIVATE @Таблица array

USE 'MS_UNF'

  WITH cte AS
  (
    SELECT TOP 5 *
      FROM Справочник.Номенклатура
     WHERE ЭтоЭлемент = FALSE
  )
  SELECT * INTO @Таблица FROM cte ORDER BY Код DESC

  PRINT 'ROW COUNT = ' + ROW_COUNT()

END

RETURN @Таблица