CREATE OR REPLACE FUNCTION set_total_price()
RETURNS TRIGGER AS $$
BEGIN
	SELECT NEW.quantity*price
	INTO NEW.total_price
	FROM Product
	WHERE id = NEW.product_id;

	RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_set_total_price
BEFORE INSERT OR UPDATE OF quantity, product_id ON Product_order
FOR EACH ROW
EXECUTE FUNCTION set_total_price();




/*Trigger: napišite trigger (i pripadnu trigger funkciju) koji se okida nakon unosa nove stavke narudžbe 
i smanji količinu na stanju odgovarajućeg proizvoda za unesenu količinu. 
Ne dopustite da stanje padne ispod nule*/
CREATE OR REPLACE FUNCTION update_stock()
RETURNS TRIGGER AS $$
BEGIN
    UPDATE Product
    SET stock_quantity = stock_quantity - NEW.quantity
    WHERE id = NEW.product_id;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_update_stock
AFTER INSERT ON Product_order
FOR EACH ROW
EXECUTE FUNCTION update_stock();




/*Funkcija: napišite funkciju koja prima id kupca i 
vraća ukupan iznos koji je taj kupac potrošio na sve svoje narudžbe*/
CREATE OR REPLACE FUNCTION customer_total_spent(p_customer_id INT)
RETURNS NUMERIC AS $$
    SELECT COALESCE(SUM(po.total_price), 0)
    FROM Orders o
    JOIN Product_order po ON po.order_id = o.id
    WHERE o.customer_id = p_customer_id;
$$ LANGUAGE sql;





/*Za svaku narudžbu ispišite ime i prezime kupca, 
broj stavki u narudžbi i ukupan iznos narudžbe*/
SELECT o.id AS narudzba_id,
       c.name,
       c.surname,
       COUNT(po.id) AS broj_stavki,
       SUM(po.total_price) AS ukupan_iznos
FROM Orders o
JOIN Customer c ON c.id = o.customer_id
JOIN Product_order po ON po.order_id = o.id
GROUP BY o.id, c.name, c.surname
ORDER BY o.id;




/*Ispišite 5 najprodavanijih proizvoda po ukupno prodanoj količini,
zajedno s nazivom kategorije*/
SELECT p.name,
       p.category,
       SUM(po.quantity) AS ukupno_prodano
FROM Product p
JOIN Product_order po ON po.product_id = p.id
GROUP BY p.id, p.name, p.category
ORDER BY ukupno_prodano DESC
LIMIT 5;








/* NEOPTIMIZIRANO */
SELECT *
FROM Orders
WHERE EXTRACT(YEAR FROM buy_date) = 2025;

/* INDEKS */
CREATE INDEX idx_orders_buy_date ON Orders (buy_date);

/* OPTIMIZIRANO */
SELECT *
FROM Orders
WHERE buy_date >= '2025-01-01'
  AND buy_date <  '2026-01-01';

/* Kad stupac stavim u funkciju EXTRACT, baza mora izračunati godinu
za svaki red u tablici pa ne može koristiti indeks, kad umjesto toga usporedim datum 
s rasponom od 1.1.2025. do 1.1.2026., baza preko indeksa odmah nađe samo te narudžbe. */







/* NEOPTIMIZIRANO */
SELECT p.name,
       (SELECT COUNT(*)
        FROM Product_order po
        WHERE po.product_id = p.id) AS broj_prodaja
FROM Product p
ORDER BY broj_prodaja DESC;

/* INDEKS */
CREATE INDEX idx_product_order_product_id ON Product_order (product_id);

/* OPTIMIZIRANO */
SELECT p.name,
       COUNT(po.id) AS broj_prodaja
FROM Product p
LEFT JOIN Product_order po ON po.product_id = p.id
GROUP BY p.id, p.name
ORDER BY broj_prodaja DESC;

/* U staroj verziji se za svaki od 2000 proizvoda posebno broje prodaje. 
U novoj se tablice spoje jednom i sve se prebroji odjednom, 
a indeks na product_id brzo nalazi stavke koje pripadaju proizvodu. */










