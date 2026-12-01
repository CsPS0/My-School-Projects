<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

class TeaResource extends JsonResource
{
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'brand_id' => $this->brand_id,
            'name' => $this->name,
            'range' => $this->range,
            'format' => $this->format,
            'qty' => $this->qty,
            'unit' => $this->unit,
            'price' => $this->price,
        ];
    }
}
