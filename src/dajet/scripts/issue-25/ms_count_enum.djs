
PRIVATE @Таблица array

USE 'MS_TEST'
  
  SELECT  Тест     = '[MS] COUNT(Перечисление.ВидНоменклатуры.Товар)'
       , _COUNT    = COUNT(Перечисление.ВидНоменклатуры.Товар)
       , _DISTINCT = COUNT(DISTINCT Перечисление.ВидНоменклатуры.Товар)
    INTO @Таблица
    FROM Справочник.Номенклатура

END

RETURN @Таблица