
PRIVATE @Таблица array

USE 'PG_TEST'
  
  SELECT  Тест     = '[PG] COUNT(Перечисление.ВидНоменклатуры.Товар)'
       , _COUNT    = COUNT(Перечисление.ВидНоменклатуры.Товар)
       , _DISTINCT = COUNT(DISTINCT Перечисление.ВидНоменклатуры.Товар)
    INTO @Таблица
    FROM Справочник.Номенклатура

END

RETURN @Таблица