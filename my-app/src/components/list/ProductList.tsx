import apple from "../../assets/apple.jpg";
import airpods from "../../assets/airpods.jpg";
import macbook from "../../assets/macbook.jpg";
import dell from "../../assets/dell.jpg";
import ps5 from "../../assets/ps5.jpg";
import samsung from "../../assets/samsung.jpg";
import ProductCard from "../ProductCard";
import type { product } from "../../Types/Product";
function ProductList() {
  let products: product[] = [
    {
      id: 1,
      name: "iPhone 18",
      brand: "Apple",
      price: 799,
      image: apple,
      inStock: true,
    },
    {
      id: 2,
      name: "Galaxy S24",
      brand: "Samsung",
      price: 899,
      image: samsung,
      inStock: true,
    },
    {
      id: 3,
      name: "MacBook Air M3",
      brand: "Apple",
      price: 1099,
      image: macbook,
      inStock: true,
    },
    {
      id: 4,
      name: "Inspiron 15",
      brand: "Dell",
      price: 649,
      image: dell,
      inStock: false,
    },
    {
      id: 5,
      name: "AirPods Pro",
      brand: "Apple",
      price: 249,
      image: airpods,
      inStock: true,
    },
    {
      id: 6,
      name: "ps5",
      brand: "Sony",
      price: 899,
      image: ps5,
      inStock: false,
    },
  ];
  return (
    <div className="product-list">
      {products.map((product) => (
        <ProductCard key={product.id} product={product} />
      ))}
    </div>
  );
}

export default ProductList;
