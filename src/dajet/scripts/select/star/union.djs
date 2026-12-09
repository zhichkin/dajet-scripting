
PRIVATE @Таблица array

USE 'MS_TEST'

  SELECT TOP 1 * INTO @Таблица
    FROM Справочник.Номенклатура WHERE Код = '00004'
   UNION ALL
  SELECT TOP 1 *
    FROM Справочник.Номенклатура WHERE Код = '00007'

  PRINT 'ROW COUNT = ' + ROW_COUNT()

END

RETURN @Таблица