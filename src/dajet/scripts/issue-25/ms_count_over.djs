
PRIVATE @Таблица array

USE 'MS_TEST'
  
  SELECT Тест = '[MS] COUNT(*) OVER()'
       , Номенклатура
       , Количество = COUNT(*) OVER(PARTITION BY Регистратор)
    INTO @Таблица
    FROM РегистрНакопления.Остатки

END

RETURN @Таблица