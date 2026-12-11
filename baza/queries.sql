select 
	c.name, c.surname, 
	count(op.product_id) as broj_stavki,
	coalesce(sum(p.price * op.count), 0) as iznos_narudzbe
from shop_order o
inner join customer c on c.id = o.customer_id
left join order_product op on op.order_id = o.id
left join product p on op.product_id = p.id
group by c.name, c.surname, o.id
order by iznos_narudzbe desc;

select
	p.*,
	coalesce(sum(op.count), 0) as prodana_kolicina
from product p
left join order_product op on op.product_id = p.id
group by p.id
order by prodana_kolicina desc;
