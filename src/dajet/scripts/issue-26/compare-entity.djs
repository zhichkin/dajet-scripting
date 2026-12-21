
PRIVATE @Таблица array
PRIVATE @Ссылка  string = '50e7ec5b-fb90-11f1-9a01-88b1112c8f17'

USE 'MS_TEST'
  
  SELECT Тест = '[MS] Сравнение ссылки и UUIDDB'
       , Ссылка, Код, Наименование
    INTO @Таблица
    FROM Справочник.Тестовый
   WHERE Ссылка IS NOT NULL AND Ссылка = UUIDDB(@Ссылка)

END

RETURN @Таблица