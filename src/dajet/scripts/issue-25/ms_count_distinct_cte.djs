
PRIVATE @Таблица array
PRIVATE @Ссылка  string = '50e7ec5b-fb90-11f1-9a01-88b1112c8f17'

USE 'MS_TEST'
  
  WITH cte AS
  (
    SELECT Булево
         , Число
         , ДатаВремя
         , Строка
         , Хранилище
         , Идентификатор
         , Выбор = CASE WHEN 1 = 1 THEN 1 END
         , Ссылка
         , ОднаСсылка
         , МногоСсылок
         , СоставнойПростой
         , СоставнойПлюсСсылка
         , СоставнойМногоСсылок
      FROM Справочник.Тестовый
  )
  SELECT Тест = '[MS] COUNT DISTINCT CTE'
       , Константа = COUNT(DISTINCT 1)
       , Параметр = COUNT(DISTINCT @Ссылка)
       , Булево = COUNT(DISTINCT Булево)
       , Число = COUNT(DISTINCT Число)
       , ДатаВремя = COUNT(DISTINCT ДатаВремя)
       , Строка = COUNT(DISTINCT Строка)
       , Бинарник = COUNT(DISTINCT Хранилище)
       , Идентификатор = COUNT(DISTINCT Идентификатор)
       , Перечисление = COUNT(DISTINCT Перечисление.ВидНоменклатуры.Услуга)
       , Выбор = COUNT(DISTINCT Выбор)
       , Ссылка = COUNT(DISTINCT Ссылка)
       , ОднаСсылка = COUNT(DISTINCT ОднаСсылка)
       , МногоСсылок = COUNT(DISTINCT МногоСсылок)
       , СоставнойПростой = COUNT(DISTINCT СоставнойПростой)
       , СоставнойПлюсСсылка = COUNT(DISTINCT СоставнойПлюсСсылка)
       , СоставнойМногоСсылок = COUNT(DISTINCT СоставнойМногоСсылок)
    INTO @Таблица
    FROM cte

END

RETURN @Таблица