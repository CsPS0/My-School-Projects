<?php

namespace App\Http\Controllers;

use App\Http\Resources\ProductResource;
use App\Models\Product;
use Illuminate\Http\Request;

class ProductController extends Controller
{
    public function index(Request $request)
    {
        $products = Product::query();

        if ($request->filled('name')) {
            $products->where('name', 'like', '%' . $request->query('name') . '%');
        }

        return ProductResource::collection($products->get());
    }

    public function show(Product $product)
    {
        return new ProductResource($product);
    }
}
