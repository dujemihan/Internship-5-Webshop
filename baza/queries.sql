create or replace function customer_total_value(bigint)
returns decimal(10,2)
as $$
declare	total decimal(10,2);
begin
	select
	coalesce(sum(op.price_per_unit * op.count), 0)
	into total
	from order_product op
	inner join shop_order o on o.id = op.order_id
	where o.customer_id = $1;
	return total;
end;
$$ language plpgsql;

select 
	c.id, c.name, c.surname,
	count(op.product_id) as broj_stavki,
	coalesce(sum(op.price_per_unit * op.count), 0) as iznos_narudzbe
from shop_order o
inner join customer c on c.id = o.customer_id
left join order_product op on op.order_id = o.id
group by c.id, c.name, c.surname, o.id
order by iznos_narudzbe desc;

select
	p.*,
	coalesce(sum(op.count), 0) as prodana_kolicina
from product p
left join order_product op on op.product_id = p.id
group by p.id
order by prodana_kolicina desc;

select c.id, c.surname, c.name,
customer_total_value(c.id) as ukupna_vrijednost
from customer c
order by ukupna_vrijednost desc;

create index idx_order_timestamp on shop_order (created_on);

explain (analyze, verbose) select * from shop_order
where extract(year from created_on) = 2025;

explain (analyze, verbose) select * from shop_order
where created_on >= '2025-01-01' and created_on < '2026-01-01';

explain (analyze, verbose)
select p.name, p.brand,
(select count(*) from order_product op
where op.product_id = p.id) as broj_prodaja
from product p
order by broj_prodaja desc;

explain (analyze, verbose)
select p.name, p.brand, count(p.id) as broj_prodaja
from product p
inner join order_product op on op.product_id = p.id
group by p.id, p.name
order by broj_prodaja desc;
