<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\SoftDeletes;

class Tea extends Model
{
    use SoftDeletes;

    protected $fillable = ['brand_id', 'name', 'range', 'format', 'qty', 'unit', 'price'];

    public function brand(): BelongsTo
    {
        return $this->belongsTo(Brand::class);
    }
}
