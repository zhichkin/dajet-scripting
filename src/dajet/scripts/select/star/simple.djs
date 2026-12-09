
PRIVATE @Таблица array

USE 'MS_TEST'

  SELECT TOP 1 * INTO @Таблица
    FROM Справочник.Номенклатура

END

RETURN @Таблица