<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

class Transaction extends Model
{
    // the transactions table has no created_at / updated_at
    public $timestamps = false;

    protected $casts = ['transaction_at' => 'datetime'];

    protected $fillable = ['transaction_at', 'note', 'amount', 'sender_account_id', 'recipient_account_id'];

    public function senderAccount(): BelongsTo
    {
        return $this->belongsTo(Account::class, 'sender_account_id');
    }

    public function recipientAccount(): BelongsTo
    {
        return $this->belongsTo(Account::class, 'recipient_account_id');
    }
}
