
PRIVATE @Таблица array

USE 'MS_TEST'

  SELECT TOP 1 Derived = Товары.Код, *
    INTO @Таблица
    FROM (SELECT * FROM Справочник.Номенклатура) AS Товары
   ORDER BY Код DESC

  PRINT 'ROW COUNT = ' + ROW_COUNT()

END

RETURN @Таблица