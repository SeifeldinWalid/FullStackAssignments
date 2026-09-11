import type { product } from "../Types/Product";

function ProductCard({ product }: { product: product }) {
  return (
    <div className="product-card">
      <img src={product.image} alt={product.name} className="product-image" />

      <div className="product-info">
        <h2>{product.name}</h2>

        <p className="brand">Brand: {product.brand}</p>

        <p className="price">${product.price}</p>

        <p className={product.inStock ? "in-stock" : "out-of-stock"}>
          {product.inStock ? "In Stock" : "Out of Stock"}
        </p>
      </div>
    </div>
  );
}

export default ProductCard;
