<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\HasMany;

class Client extends Model
{
    protected $fillable = ['name', 'birth_date', 'birth_place', 'ssn_last_4_digits'];

    public function accounts(): HasMany
    {
        return $this->hasMany(Account::class);
    }
}
