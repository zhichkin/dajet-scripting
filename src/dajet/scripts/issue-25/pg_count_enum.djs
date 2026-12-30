
PRIVATE @Таблица array

USE 'PG_TEST'
  
  SELECT Тест = '[PG] COUNT(*) OVER()'
       , Номенклатура
       , Количество = COUNT(*) OVER(PARTITION BY Регистратор)
    INTO @Таблица
    FROM РегистрНакопления.Остатки

END

RETURN @Таблица