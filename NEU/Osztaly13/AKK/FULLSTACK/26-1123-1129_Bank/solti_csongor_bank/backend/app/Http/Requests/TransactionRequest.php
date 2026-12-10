<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

class TransactionRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    public function rules(): array
    {
        return [
            'note' => ['nullable', 'string', 'max:255'],
            'amount' => ['required', 'numeric', 'min:0'],
            'sender_account_id' => ['required', 'integer', 'exists:accounts,id'],
            'recipient_account_id' => ['required', 'integer', 'exists:accounts,id', 'different:sender_account_id'],
        ];
    }
}
