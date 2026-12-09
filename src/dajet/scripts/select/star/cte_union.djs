
PRIVATE @Таблица array

USE 'MS_TEST'

  WITH cte AS
  (
    SELECT TOP 1 * FROM Справочник.Номенклатура WHERE Код = '00003'
     UNION ALL
    SELECT TOP 1 * FROM Справочник.Номенклатура WHERE Код = '00005'
  )
  SELECT * INTO @Таблица FROM cte ORDER BY Код DESC

  PRINT 'ROW COUNT = ' + ROW_COUNT()

END

RETURN @Таблица