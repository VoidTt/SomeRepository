package com.example.myapplication;
import android.app.Activity;
import android.os.Bundle;
import android.widget.EditText;
import android.widget.TextView;
public class MainActivity extends Activity {
    private EditText first;
    private EditText second;
    private TextView result;

    @Override
    public void onCreate(Bundle state) {
        super.onCreate(state);
        setContentView(R.layout.activity_main);
        first = findViewById(R.id.firstNumber);
        second = findViewById(R.id.secondNumber);
        result = findViewById(R.id.result);
        findViewById(R.id.addButton).setOnClickListener(v -> calculate('+'));
        findViewById(R.id.subtractButton).setOnClickListener(v -> calculate('-'));
        findViewById(R.id.multiplyButton).setOnClickListener(v -> calculate('*'));
        findViewById(R.id.divideButton).setOnClickListener(v -> calculate('/'));
        if (state != null) {
            result.setText(state.getString("result", "Результат"));
        }
    }

    private void calculate(char operation) {
        try {
            double a = Double.parseDouble(first.getText().toString().replace(',', '.'));
            double b = Double.parseDouble(second.getText().toString().replace(',', '.'));
            if (!Double.isFinite(a) || !Double.isFinite(b)) {
                result.setText("Введите два конечных числа");
                return;
            }
            if (operation == '/' && b == 0) {
                result.setText("На ноль делить нельзя");
                return;
            }

            double value;
            switch (operation) {
                case '+': value = a + b; break;
                case '-': value = a - b; break;
                case '*': value = a * b; break;
                default: value = a / b;
            }
            result.setText(Double.isFinite(value) ? Double.toString(value) : "Слишком большое число");
        } catch (NumberFormatException e) {
            result.setText("Введите два числа");
        }
    }

    @Override
    protected void onSaveInstanceState(Bundle state) {
        state.putString("result", result.getText().toString());
        super.onSaveInstanceState(state);
    }
}
